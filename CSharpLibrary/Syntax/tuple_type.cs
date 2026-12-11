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
	// class associated with syntax rule tuple-type
	//

	[DataContract]
	public class	tuple_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule tuple-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule tuple-type
		{
			g_tuple_type_1 = 1,	// '(' tuple-type-element-set ')'

		};
		#endregion
		#region production markers associated with the syntax rule tuple-type

		// markers associated with production: tuple-type -> '(' tuple-type-element-set ')'

		public enum production_marker_1 : ushort
		{
			m_tuple_type_element_set,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule tuple-type

		// Constructor declaration(s) associated with production(s) of syntax rule tuple-type

		//
		// Constructor associated with the following production(s)
		// tuple-type -> '(' tuple-type-element-set ')'

		//

		public tuple_type (SyntaxTreeToken p_token, tuple_type_element_set p_tuple_type_element_set, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._tuple_type_ID, (uint) production_kind.g_tuple_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_tuple_type_element_set = p_tuple_type_element_set;
			children[2] = m_rrb = p_token_1;
		}

		public tuple_type () { }

		// Copy constructor

		public tuple_type (tuple_type p_tuple_type) : base (p_tuple_type.id, p_tuple_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_tuple_type.appInfo;
			switch ((production_kind) p_tuple_type.kind)
			{
				case production_kind.g_tuple_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_tuple_type.m_lrb != null) ? new SyntaxTreeToken (p_tuple_type.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_tuple_type_element_set = (p_tuple_type.m_tuple_type_element_set != null) ? new tuple_type_element_set (p_tuple_type.m_tuple_type_element_set) : null) != null) m_tuple_type_element_set.parent = this;
					if ((children [2] = m_rrb = (p_tuple_type.m_rrb != null) ? new SyntaxTreeToken (p_tuple_type.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "tuple_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new tuple_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_tuple_type_element_set?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule tuple-type

		// Content changing function(s) associated with production(s) of syntax rule tuple-type

		//
		// Content changing function associated with following production(s)
		// tuple-type -> '(' tuple-type-element-set ')'

		//

		public void change(SyntaxTreeToken p_token, tuple_type_element_set p_tuple_type_element_set, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_tuple_type_element_set = p_tuple_type_element_set;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule tuple-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_tuple_type_element_set != null) && m_tuple_type_element_set.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule tuple-type

		//
		// emit production tree node associated with any production of syntax rule tuple-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_tuple_type_1:
					// emit syntax tree node associated with production
					// tuple-type: '(' tuple-type-element-set ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_tuple_type_element_set.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule tuple-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "tuple_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_tuple_type_1:
					// emit syntax tree node associated with production
					// tuple-type: '(' tuple-type-element-set ')'

					s += "lrb";
					s += ' ';
					s += m_tuple_type_element_set.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule tuple-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			tuple_type.production_kind kind = (tuple_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case tuple_type.production_kind.g_tuple_type_1:
					// traverse syntax tree node associated with production
					// tuple-type: '(' tuple-type-element-set ')'

						m_lrb.Visit (visitor, appData);
						m_tuple_type_element_set.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_tuple_type_element_set?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule tuple-type
		//

		public void _init ()
		{
			m_lrb = null;
			m_tuple_type_element_set = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule tuple-type

		// counter of all nodes associated with syntax rule tuple-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule tuple-type
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_tuple_type_element_set")] public tuple_type_element_set m_tuple_type_element_set { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule tuple-type

		// delegate function (callback) prototype associated with syntax rule tuple-type
		public delegate bool tuple_type_Callback (SyntaxTreeCallbackReason reason, tuple_type.production_kind kind, tuple_type p_tuple_type);

		// event associated with syntax rule tuple-type
		public event tuple_type_Callback tuple_type_Event;

		// event trigger associated with syntax rule tuple-type
		public bool Raise_tuple_type_Event (SyntaxTreeCallbackReason reason, tuple_type.production_kind kind, tuple_type p_tuple_type)
		{
			bool? status = tuple_type_Event?.Invoke (reason, kind, p_tuple_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule tuple-type
		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type
		//

		public void Traverse (tuple_type p_tuple_type)
		{
			if (p_tuple_type.isLocked())
				return;
			p_tuple_type.dolock();
			tuple_type.production_kind kind = (tuple_type.production_kind) p_tuple_type.kind;
			p_tuple_type.turn_reset ();
			if (Raise_tuple_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_tuple_type))
			switch (kind)
			{
				case tuple_type.production_kind.g_tuple_type_1:
					// traverse syntax tree node associated with production
					// tuple-type: '(' tuple-type-element-set ')'

					if (Raise_tuple_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_type))
						Traverse (p_tuple_type.m_tuple_type_element_set);
					p_tuple_type.turn_inc ();
					Raise_tuple_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_type);
				break;
			}
			Raise_tuple_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_tuple_type);
			p_tuple_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type
		//

		public void TraverseCommon (tuple_type p_tuple_type)
		{
			tuple_type.production_kind kind = (tuple_type.production_kind) p_tuple_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_tuple_type))
			switch (kind)
			{
				case tuple_type.production_kind.g_tuple_type_1:
					// traverse syntax tree node associated with production
					// tuple-type: '(' tuple-type-element-set ')'

						TraverseCommon (p_tuple_type.m_lrb);
						TraverseCommon (p_tuple_type.m_tuple_type_element_set);
						TraverseCommon (p_tuple_type.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_tuple_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule tuple-type

		//
		// create syntax tree node associated with production
		// tuple-type: '(' tuple-type-element-set ')'

		//

		public tuple_type tuple_type_1 (SyntaxTreeToken p_token, tuple_type_element_set p_tuple_type_element_set, SyntaxTreeToken p_token_1)
		{
			tuple_type p_tuple_type_ref = new tuple_type(p_token, p_tuple_type_element_set, p_token_1);
			p_token.parent = p_tuple_type_ref;
			p_tuple_type_element_set.parent = p_tuple_type_ref;
			p_token_1.parent = p_tuple_type_ref;
			Raise_tuple_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_type.production_kind.g_tuple_type_1, p_tuple_type_ref);
			return p_tuple_type_ref;
		}
		#endregion
	};
}
