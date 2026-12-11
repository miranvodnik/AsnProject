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
	// class associated with syntax rule tuple-expression
	//

	[DataContract]
	public class	tuple_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule tuple-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule tuple-expression
		{
			g_tuple_expression_1 = 1,	// '(' tuple-element-set ')'

			g_tuple_expression_2 = 2,	// deconstruction-expression

		};
		#endregion
		#region production markers associated with the syntax rule tuple-expression

		// markers associated with production: tuple-expression -> '(' tuple-element-set ')'

		public enum production_marker_1 : ushort
		{
			m_tuple_element_set,
			final
		};

		// markers associated with production: tuple-expression -> deconstruction-expression

		public enum production_marker_2 : ushort
		{
			m_deconstruction_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule tuple-expression

		// Constructor declaration(s) associated with production(s) of syntax rule tuple-expression

		//
		// Constructor associated with the following production(s)
		// tuple-expression -> '(' tuple-element-set ')'

		//

		public tuple_expression (SyntaxTreeToken p_token, tuple_element_set p_tuple_element_set, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._tuple_expression_ID, (uint) production_kind.g_tuple_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_tuple_element_set = p_tuple_element_set;
			children[2] = m_rrb = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// tuple-expression -> deconstruction-expression

		//

		public tuple_expression (deconstruction_expression p_deconstruction_expression) : base ((uint) ProductionID._tuple_expression_ID, (uint) production_kind.g_tuple_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_deconstruction_expression = p_deconstruction_expression;
		}

		public tuple_expression () { }

		// Copy constructor

		public tuple_expression (tuple_expression p_tuple_expression) : base (p_tuple_expression.id, p_tuple_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_tuple_expression.appInfo;
			switch ((production_kind) p_tuple_expression.kind)
			{
				case production_kind.g_tuple_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_tuple_expression.m_lrb != null) ? new SyntaxTreeToken (p_tuple_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_tuple_element_set = (p_tuple_expression.m_tuple_element_set != null) ? new tuple_element_set (p_tuple_expression.m_tuple_element_set) : null) != null) m_tuple_element_set.parent = this;
					if ((children [2] = m_rrb = (p_tuple_expression.m_rrb != null) ? new SyntaxTreeToken (p_tuple_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_tuple_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_deconstruction_expression = (p_tuple_expression.m_deconstruction_expression != null) ? new deconstruction_expression (p_tuple_expression.m_deconstruction_expression) : null) != null) m_deconstruction_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "tuple_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new tuple_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_tuple_element_set?.Dispose ();
			m_rrb?.Dispose ();
			m_deconstruction_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule tuple-expression

		// Content changing function(s) associated with production(s) of syntax rule tuple-expression

		//
		// Content changing function associated with following production(s)
		// tuple-expression -> '(' tuple-element-set ')'

		//

		public void change(SyntaxTreeToken p_token, tuple_element_set p_tuple_element_set, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_tuple_element_set = p_tuple_element_set;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// tuple-expression -> deconstruction-expression

		//

		public void change(deconstruction_expression p_deconstruction_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_deconstruction_expression = p_deconstruction_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule tuple-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_tuple_element_set != null) && m_tuple_element_set.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_deconstruction_expression != null) && m_deconstruction_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule tuple-expression

		//
		// emit production tree node associated with any production of syntax rule tuple-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_tuple_expression_1:
					// emit syntax tree node associated with production
					// tuple-expression: '(' tuple-element-set ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_tuple_element_set.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_tuple_expression_2:
					// emit syntax tree node associated with production
					// tuple-expression: deconstruction-expression

					s += m_deconstruction_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule tuple-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "tuple_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_tuple_expression_1:
					// emit syntax tree node associated with production
					// tuple-expression: '(' tuple-element-set ')'

					s += "lrb";
					s += ' ';
					s += m_tuple_element_set.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_tuple_expression_2:
					// emit syntax tree node associated with production
					// tuple-expression: deconstruction-expression

					s += m_deconstruction_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule tuple-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			tuple_expression.production_kind kind = (tuple_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case tuple_expression.production_kind.g_tuple_expression_1:
					// traverse syntax tree node associated with production
					// tuple-expression: '(' tuple-element-set ')'

						m_lrb.Visit (visitor, appData);
						m_tuple_element_set.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case tuple_expression.production_kind.g_tuple_expression_2:
					// traverse syntax tree node associated with production
					// tuple-expression: deconstruction-expression

						m_deconstruction_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_tuple_element_set?.reparent (this);
			m_rrb?.reparent (this);
			m_deconstruction_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule tuple-expression
		//

		public void _init ()
		{
			m_lrb = null;
			m_tuple_element_set = null;
			m_rrb = null;
			m_deconstruction_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule tuple-expression

		// counter of all nodes associated with syntax rule tuple-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule tuple-expression
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_tuple_element_set")] public tuple_element_set m_tuple_element_set { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_deconstruction_expression")] public deconstruction_expression m_deconstruction_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule tuple-expression

		// delegate function (callback) prototype associated with syntax rule tuple-expression
		public delegate bool tuple_expression_Callback (SyntaxTreeCallbackReason reason, tuple_expression.production_kind kind, tuple_expression p_tuple_expression);

		// event associated with syntax rule tuple-expression
		public event tuple_expression_Callback tuple_expression_Event;

		// event trigger associated with syntax rule tuple-expression
		public bool Raise_tuple_expression_Event (SyntaxTreeCallbackReason reason, tuple_expression.production_kind kind, tuple_expression p_tuple_expression)
		{
			bool? status = tuple_expression_Event?.Invoke (reason, kind, p_tuple_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule tuple-expression
		//
		// traverse syntax tree node associated with any production of syntax rule tuple-expression
		//

		public void Traverse (tuple_expression p_tuple_expression)
		{
			if (p_tuple_expression.isLocked())
				return;
			p_tuple_expression.dolock();
			tuple_expression.production_kind kind = (tuple_expression.production_kind) p_tuple_expression.kind;
			p_tuple_expression.turn_reset ();
			if (Raise_tuple_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_tuple_expression))
			switch (kind)
			{
				case tuple_expression.production_kind.g_tuple_expression_1:
					// traverse syntax tree node associated with production
					// tuple-expression: '(' tuple-element-set ')'

					if (Raise_tuple_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_expression))
						Traverse (p_tuple_expression.m_tuple_element_set);
					p_tuple_expression.turn_inc ();
					Raise_tuple_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_expression);
				break;
				case tuple_expression.production_kind.g_tuple_expression_2:
					// traverse syntax tree node associated with production
					// tuple-expression: deconstruction-expression

					if (Raise_tuple_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_expression))
						Traverse (p_tuple_expression.m_deconstruction_expression);
					p_tuple_expression.turn_inc ();
					Raise_tuple_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_expression);
				break;
			}
			Raise_tuple_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_tuple_expression);
			p_tuple_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-expression
		//

		public void TraverseCommon (tuple_expression p_tuple_expression)
		{
			tuple_expression.production_kind kind = (tuple_expression.production_kind) p_tuple_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_tuple_expression))
			switch (kind)
			{
				case tuple_expression.production_kind.g_tuple_expression_1:
					// traverse syntax tree node associated with production
					// tuple-expression: '(' tuple-element-set ')'

						TraverseCommon (p_tuple_expression.m_lrb);
						TraverseCommon (p_tuple_expression.m_tuple_element_set);
						TraverseCommon (p_tuple_expression.m_rrb);
				break;
				case tuple_expression.production_kind.g_tuple_expression_2:
					// traverse syntax tree node associated with production
					// tuple-expression: deconstruction-expression

						TraverseCommon (p_tuple_expression.m_deconstruction_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_tuple_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule tuple-expression

		//
		// create syntax tree node associated with production
		// tuple-expression: '(' tuple-element-set ')'

		//

		public tuple_expression tuple_expression_1 (SyntaxTreeToken p_token, tuple_element_set p_tuple_element_set, SyntaxTreeToken p_token_1)
		{
			tuple_expression p_tuple_expression_ref = new tuple_expression(p_token, p_tuple_element_set, p_token_1);
			p_token.parent = p_tuple_expression_ref;
			p_tuple_element_set.parent = p_tuple_expression_ref;
			p_token_1.parent = p_tuple_expression_ref;
			Raise_tuple_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_expression.production_kind.g_tuple_expression_1, p_tuple_expression_ref);
			return p_tuple_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// tuple-expression: deconstruction-expression

		//

		public tuple_expression tuple_expression_2 (deconstruction_expression p_deconstruction_expression)
		{
			tuple_expression p_tuple_expression_ref = new tuple_expression(p_deconstruction_expression);
			p_deconstruction_expression.parent = p_tuple_expression_ref;
			Raise_tuple_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_expression.production_kind.g_tuple_expression_2, p_tuple_expression_ref);
			return p_tuple_expression_ref;
		}
		#endregion
	};
}
