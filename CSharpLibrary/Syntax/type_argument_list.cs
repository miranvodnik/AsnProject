//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule type-argument-list
	//

	[DataContract]
	public class	type_argument_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-argument-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-argument-list
		{
			g_type_argument_list_1 = 1,	// '<' type-arguments '>'

		};
		#endregion
		#region production markers associated with the syntax rule type-argument-list

		// markers associated with production: type-argument-list -> '<' type-arguments '>'

		public enum production_marker_1 : ushort
		{
			m_type_arguments,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-argument-list

		// Constructor declaration(s) associated with production(s) of syntax rule type-argument-list

		//
		// Constructor associated with the following production(s)
		// type-argument-list -> '<' type-arguments '>'

		//

		public type_argument_list (SyntaxTreeToken p_token, type_arguments p_type_arguments, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._type_argument_list_ID, (uint) production_kind.g_type_argument_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lt_op = p_token;
			children[1] = m_type_arguments = p_type_arguments;
			children[2] = m_gt_op = p_token_1;
		}

		public type_argument_list () { }

		// Copy constructor

		public type_argument_list (type_argument_list p_type_argument_list) : base (p_type_argument_list.id, p_type_argument_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_argument_list.appInfo;
			switch ((production_kind) p_type_argument_list.kind)
			{
				case production_kind.g_type_argument_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lt_op = (p_type_argument_list.m_lt_op != null) ? new SyntaxTreeToken (p_type_argument_list.m_lt_op) : null) != null) m_lt_op.parent = this;
					if ((children [1] = m_type_arguments = (p_type_argument_list.m_type_arguments != null) ? new type_arguments (p_type_argument_list.m_type_arguments) : null) != null) m_type_arguments.parent = this;
					if ((children [2] = m_gt_op = (p_type_argument_list.m_gt_op != null) ? new SyntaxTreeToken (p_type_argument_list.m_gt_op) : null) != null) m_gt_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_argument_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_argument_list (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lt_op?.Dispose ();
			m_type_arguments?.Dispose ();
			m_gt_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-argument-list

		// Content changing function(s) associated with production(s) of syntax rule type-argument-list

		//
		// Content changing function associated with following production(s)
		// type-argument-list -> '<' type-arguments '>'

		//

		public void change(SyntaxTreeToken p_token, type_arguments p_type_arguments, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_argument_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lt_op = p_token;
			children [1] = m_type_arguments = p_type_arguments;
			children [2] = m_gt_op = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-argument-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lt_op != null) && m_lt_op.checkInclusion (element) ||
				(m_type_arguments != null) && m_type_arguments.checkInclusion (element) ||
				(m_gt_op != null) && m_gt_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-argument-list

		//
		// emit production tree node associated with any production of syntax rule type-argument-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_argument_list_1:
					// emit syntax tree node associated with production
					// type-argument-list: '<' type-arguments '>'

					s += m_lt_op.Emit (depth - 1);
					s += " ";
					s += m_type_arguments.Emit (depth - 1);
					s += " ";
					s += m_gt_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-argument-list
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_argument_list (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_argument_list_1:
					// emit syntax tree node associated with production
					// type-argument-list: '<' type-arguments '>'

					s += "lt_op";
					s += ' ';
					s += m_type_arguments.EmitProductionTree (depth - 1);
					s += ' ';
					s += "gt_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-argument-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-argument-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_argument_list.production_kind kind = (type_argument_list.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_argument_list.production_kind.g_type_argument_list_1:
					// traverse syntax tree node associated with production
					// type-argument-list: '<' type-arguments '>'

						m_lt_op.Visit (visitor, appData);
						m_type_arguments.Visit (visitor, appData);
						m_gt_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lt_op?.reparent (this);
			m_type_arguments?.reparent (this);
			m_gt_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-argument-list
		//

		public void _init ()
		{
			m_lt_op = null;
			m_type_arguments = null;
			m_gt_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-argument-list

		// counter of all nodes associated with syntax rule type-argument-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-argument-list
		[DataMember (Name = "m_lt_op")] public SyntaxTreeToken m_lt_op { get; private set; }
		[DataMember (Name = "m_type_arguments")] public type_arguments m_type_arguments { get; private set; }
		[DataMember (Name = "m_gt_op")] public SyntaxTreeToken m_gt_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-argument-list

		// delegate function (callback) prototype associated with syntax rule type-argument-list
		public delegate bool type_argument_list_Callback (SyntaxTreeCallbackReason reason, type_argument_list.production_kind kind, type_argument_list p_type_argument_list);

		// event associated with syntax rule type-argument-list
		public event type_argument_list_Callback type_argument_list_Event;

		// event trigger associated with syntax rule type-argument-list
		public bool Raise_type_argument_list_Event (SyntaxTreeCallbackReason reason, type_argument_list.production_kind kind, type_argument_list p_type_argument_list)
		{
			bool? status = type_argument_list_Event?.Invoke (reason, kind, p_type_argument_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-argument-list
		//
		// traverse syntax tree node associated with any production of syntax rule type-argument-list
		//

		public void Traverse (type_argument_list p_type_argument_list)
		{
			if (p_type_argument_list.isLocked())
				return;
			p_type_argument_list.dolock();
			type_argument_list.production_kind kind = (type_argument_list.production_kind) p_type_argument_list.kind;
			p_type_argument_list.turn_reset ();
			if (Raise_type_argument_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_argument_list))
			switch (kind)
			{
				case type_argument_list.production_kind.g_type_argument_list_1:
					// traverse syntax tree node associated with production
					// type-argument-list: '<' type-arguments '>'

					if (Raise_type_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_argument_list))
						Traverse (p_type_argument_list.m_type_arguments);
					p_type_argument_list.turn_inc ();
					Raise_type_argument_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_argument_list);
				break;
			}
			Raise_type_argument_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_argument_list);
			p_type_argument_list.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-argument-list
		//

		public void TraverseCommon (type_argument_list p_type_argument_list)
		{
			type_argument_list.production_kind kind = (type_argument_list.production_kind) p_type_argument_list.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_argument_list))
			switch (kind)
			{
				case type_argument_list.production_kind.g_type_argument_list_1:
					// traverse syntax tree node associated with production
					// type-argument-list: '<' type-arguments '>'

						TraverseCommon (p_type_argument_list.m_lt_op);
						TraverseCommon (p_type_argument_list.m_type_arguments);
						TraverseCommon (p_type_argument_list.m_gt_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_argument_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-argument-list

		//
		// create syntax tree node associated with production
		// type-argument-list: '<' type-arguments '>'

		//

		public type_argument_list type_argument_list_1 (SyntaxTreeToken p_token, type_arguments p_type_arguments, SyntaxTreeToken p_token_1)
		{
			type_argument_list p_type_argument_list_ref = new type_argument_list(p_token, p_type_arguments, p_token_1);
			p_token.parent = p_type_argument_list_ref;
			p_type_arguments.parent = p_type_argument_list_ref;
			p_token_1.parent = p_type_argument_list_ref;
			Raise_type_argument_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_argument_list.production_kind.g_type_argument_list_1, p_type_argument_list_ref);
			return p_type_argument_list_ref;
		}
		#endregion
	};
}
