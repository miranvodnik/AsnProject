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
	// class associated with syntax rule generic-dimension-specifier
	//

	[DataContract]
	public class	generic_dimension_specifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule generic-dimension-specifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule generic-dimension-specifier
		{
			g_generic_dimension_specifier_1 = 1,	// '<' commas-optional '>'

		};
		#endregion
		#region production markers associated with the syntax rule generic-dimension-specifier

		// markers associated with production: generic-dimension-specifier -> '<' commas-optional '>'

		public enum production_marker_1 : ushort
		{
			m_commas_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule generic-dimension-specifier

		// Constructor declaration(s) associated with production(s) of syntax rule generic-dimension-specifier

		//
		// Constructor associated with the following production(s)
		// generic-dimension-specifier -> '<' commas-optional '>'

		//

		public generic_dimension_specifier (SyntaxTreeToken p_token, commas_optional p_commas_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._generic_dimension_specifier_ID, (uint) production_kind.g_generic_dimension_specifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lt_op = p_token;
			children[1] = m_commas_optional = p_commas_optional;
			children[2] = m_gt_op = p_token_1;
		}

		public generic_dimension_specifier () { }

		// Copy constructor

		public generic_dimension_specifier (generic_dimension_specifier p_generic_dimension_specifier) : base (p_generic_dimension_specifier.id, p_generic_dimension_specifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_generic_dimension_specifier.appInfo;
			switch ((production_kind) p_generic_dimension_specifier.kind)
			{
				case production_kind.g_generic_dimension_specifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lt_op = (p_generic_dimension_specifier.m_lt_op != null) ? new SyntaxTreeToken (p_generic_dimension_specifier.m_lt_op) : null) != null) m_lt_op.parent = this;
					if ((children [1] = m_commas_optional = (p_generic_dimension_specifier.m_commas_optional != null) ? new commas_optional (p_generic_dimension_specifier.m_commas_optional) : null) != null) m_commas_optional.parent = this;
					if ((children [2] = m_gt_op = (p_generic_dimension_specifier.m_gt_op != null) ? new SyntaxTreeToken (p_generic_dimension_specifier.m_gt_op) : null) != null) m_gt_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "generic_dimension_specifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new generic_dimension_specifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lt_op?.Dispose ();
			m_commas_optional?.Dispose ();
			m_gt_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule generic-dimension-specifier

		// Content changing function(s) associated with production(s) of syntax rule generic-dimension-specifier

		//
		// Content changing function associated with following production(s)
		// generic-dimension-specifier -> '<' commas-optional '>'

		//

		public void change(SyntaxTreeToken p_token, commas_optional p_commas_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_generic_dimension_specifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lt_op = p_token;
			children [1] = m_commas_optional = p_commas_optional;
			children [2] = m_gt_op = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule generic-dimension-specifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lt_op != null) && m_lt_op.checkInclusion (element) ||
				(m_commas_optional != null) && m_commas_optional.checkInclusion (element) ||
				(m_gt_op != null) && m_gt_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule generic-dimension-specifier

		//
		// emit production tree node associated with any production of syntax rule generic-dimension-specifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_generic_dimension_specifier_1:
					// emit syntax tree node associated with production
					// generic-dimension-specifier: '<' commas-optional '>'

					s += m_lt_op.Emit (depth - 1);
					s += " ";
					s += m_commas_optional.Emit (depth - 1);
					s += " ";
					s += m_gt_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule generic-dimension-specifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "generic_dimension_specifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_generic_dimension_specifier_1:
					// emit syntax tree node associated with production
					// generic-dimension-specifier: '<' commas-optional '>'

					s += "lt_op";
					s += ' ';
					s += m_commas_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "gt_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule generic-dimension-specifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule generic-dimension-specifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			generic_dimension_specifier.production_kind kind = (generic_dimension_specifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case generic_dimension_specifier.production_kind.g_generic_dimension_specifier_1:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier: '<' commas-optional '>'

						m_lt_op.Visit (visitor, appData);
						m_commas_optional.Visit (visitor, appData);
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
			m_commas_optional?.reparent (this);
			m_gt_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule generic-dimension-specifier
		//

		public void _init ()
		{
			m_lt_op = null;
			m_commas_optional = null;
			m_gt_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule generic-dimension-specifier

		// counter of all nodes associated with syntax rule generic-dimension-specifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule generic-dimension-specifier
		[DataMember (Name = "m_lt_op")] public SyntaxTreeToken m_lt_op { get; private set; }
		[DataMember (Name = "m_commas_optional")] public commas_optional m_commas_optional { get; private set; }
		[DataMember (Name = "m_gt_op")] public SyntaxTreeToken m_gt_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule generic-dimension-specifier

		// delegate function (callback) prototype associated with syntax rule generic-dimension-specifier
		public delegate bool generic_dimension_specifier_Callback (SyntaxTreeCallbackReason reason, generic_dimension_specifier.production_kind kind, generic_dimension_specifier p_generic_dimension_specifier);

		// event associated with syntax rule generic-dimension-specifier
		public event generic_dimension_specifier_Callback generic_dimension_specifier_Event;

		// event trigger associated with syntax rule generic-dimension-specifier
		public bool Raise_generic_dimension_specifier_Event (SyntaxTreeCallbackReason reason, generic_dimension_specifier.production_kind kind, generic_dimension_specifier p_generic_dimension_specifier)
		{
			bool? status = generic_dimension_specifier_Event?.Invoke (reason, kind, p_generic_dimension_specifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule generic-dimension-specifier
		//
		// traverse syntax tree node associated with any production of syntax rule generic-dimension-specifier
		//

		public void Traverse (generic_dimension_specifier p_generic_dimension_specifier)
		{
			if (p_generic_dimension_specifier.isLocked())
				return;
			p_generic_dimension_specifier.dolock();
			generic_dimension_specifier.production_kind kind = (generic_dimension_specifier.production_kind) p_generic_dimension_specifier.kind;
			p_generic_dimension_specifier.turn_reset ();
			if (Raise_generic_dimension_specifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_generic_dimension_specifier))
			switch (kind)
			{
				case generic_dimension_specifier.production_kind.g_generic_dimension_specifier_1:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier: '<' commas-optional '>'

					if (Raise_generic_dimension_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_generic_dimension_specifier))
						Traverse (p_generic_dimension_specifier.m_commas_optional);
					p_generic_dimension_specifier.turn_inc ();
					Raise_generic_dimension_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_generic_dimension_specifier);
				break;
			}
			Raise_generic_dimension_specifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_generic_dimension_specifier);
			p_generic_dimension_specifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule generic-dimension-specifier
		//

		public void TraverseCommon (generic_dimension_specifier p_generic_dimension_specifier)
		{
			generic_dimension_specifier.production_kind kind = (generic_dimension_specifier.production_kind) p_generic_dimension_specifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_generic_dimension_specifier))
			switch (kind)
			{
				case generic_dimension_specifier.production_kind.g_generic_dimension_specifier_1:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier: '<' commas-optional '>'

						TraverseCommon (p_generic_dimension_specifier.m_lt_op);
						TraverseCommon (p_generic_dimension_specifier.m_commas_optional);
						TraverseCommon (p_generic_dimension_specifier.m_gt_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_generic_dimension_specifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule generic-dimension-specifier

		//
		// create syntax tree node associated with production
		// generic-dimension-specifier: '<' commas-optional '>'

		//

		public generic_dimension_specifier generic_dimension_specifier_1 (SyntaxTreeToken p_token, commas_optional p_commas_optional, SyntaxTreeToken p_token_1)
		{
			generic_dimension_specifier p_generic_dimension_specifier_ref = new generic_dimension_specifier(p_token, p_commas_optional, p_token_1);
			p_token.parent = p_generic_dimension_specifier_ref;
			p_commas_optional.parent = p_generic_dimension_specifier_ref;
			p_token_1.parent = p_generic_dimension_specifier_ref;
			Raise_generic_dimension_specifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, generic_dimension_specifier.production_kind.g_generic_dimension_specifier_1, p_generic_dimension_specifier_ref);
			return p_generic_dimension_specifier_ref;
		}
		#endregion
	};
}
