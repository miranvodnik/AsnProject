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
	// class associated with syntax rule element-initializer
	//

	[DataContract]
	public class	element_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule element-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule element-initializer
		{
			g_element_initializer_1 = 1,	// non-assignment-expression

			g_element_initializer_2 = 2,	// '{' expression-list '}'

		};
		#endregion
		#region production markers associated with the syntax rule element-initializer

		// markers associated with production: element-initializer -> non-assignment-expression

		public enum production_marker_1 : ushort
		{
			m_non_assignment_expression,
			final
		};

		// markers associated with production: element-initializer -> '{' expression-list '}'

		public enum production_marker_2 : ushort
		{
			m_expression_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule element-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule element-initializer

		//
		// Constructor associated with the following production(s)
		// element-initializer -> non-assignment-expression

		//

		public element_initializer (non_assignment_expression p_non_assignment_expression) : base ((uint) ProductionID._element_initializer_ID, (uint) production_kind.g_element_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_non_assignment_expression = p_non_assignment_expression;
		}

		//
		// Constructor associated with the following production(s)
		// element-initializer -> '{' expression-list '}'

		//

		public element_initializer (SyntaxTreeToken p_token, expression_list p_expression_list, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._element_initializer_ID, (uint) production_kind.g_element_initializer_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lcb = p_token;
			children[1] = m_expression_list = p_expression_list;
			children[2] = m_rcb = p_token_1;
		}

		public element_initializer () { }

		// Copy constructor

		public element_initializer (element_initializer p_element_initializer) : base (p_element_initializer.id, p_element_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_element_initializer.appInfo;
			switch ((production_kind) p_element_initializer.kind)
			{
				case production_kind.g_element_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_non_assignment_expression = (p_element_initializer.m_non_assignment_expression != null) ? new non_assignment_expression (p_element_initializer.m_non_assignment_expression) : null) != null) m_non_assignment_expression.parent = this;
					break;
				case production_kind.g_element_initializer_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lcb = (p_element_initializer.m_lcb != null) ? new SyntaxTreeToken (p_element_initializer.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_expression_list = (p_element_initializer.m_expression_list != null) ? new expression_list (p_element_initializer.m_expression_list) : null) != null) m_expression_list.parent = this;
					if ((children [2] = m_rcb = (p_element_initializer.m_rcb != null) ? new SyntaxTreeToken (p_element_initializer.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "element_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new element_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_non_assignment_expression?.Dispose ();
			m_lcb?.Dispose ();
			m_expression_list?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule element-initializer

		// Content changing function(s) associated with production(s) of syntax rule element-initializer

		//
		// Content changing function associated with following production(s)
		// element-initializer -> non-assignment-expression

		//

		public void change(non_assignment_expression p_non_assignment_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_element_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_non_assignment_expression = p_non_assignment_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// element-initializer -> '{' expression-list '}'

		//

		public void change(SyntaxTreeToken p_token, expression_list p_expression_list, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_element_initializer_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lcb = p_token;
			children [1] = m_expression_list = p_expression_list;
			children [2] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule element-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_non_assignment_expression != null) && m_non_assignment_expression.checkInclusion (element) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_expression_list != null) && m_expression_list.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule element-initializer

		//
		// emit production tree node associated with any production of syntax rule element-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_element_initializer_1:
					// emit syntax tree node associated with production
					// element-initializer: non-assignment-expression

					s += m_non_assignment_expression.Emit (depth - 1);
				break;
				case production_kind.g_element_initializer_2:
					// emit syntax tree node associated with production
					// element-initializer: '{' expression-list '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_expression_list.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule element-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "element_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_element_initializer_1:
					// emit syntax tree node associated with production
					// element-initializer: non-assignment-expression

					s += m_non_assignment_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_element_initializer_2:
					// emit syntax tree node associated with production
					// element-initializer: '{' expression-list '}'

					s += "lcb";
					s += ' ';
					s += m_expression_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule element-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			element_initializer.production_kind kind = (element_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case element_initializer.production_kind.g_element_initializer_1:
					// traverse syntax tree node associated with production
					// element-initializer: non-assignment-expression

						m_non_assignment_expression.Visit (visitor, appData);
				break;
				case element_initializer.production_kind.g_element_initializer_2:
					// traverse syntax tree node associated with production
					// element-initializer: '{' expression-list '}'

						m_lcb.Visit (visitor, appData);
						m_expression_list.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_non_assignment_expression?.reparent (this);
			m_lcb?.reparent (this);
			m_expression_list?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule element-initializer
		//

		public void _init ()
		{
			m_non_assignment_expression = null;
			m_lcb = null;
			m_expression_list = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule element-initializer

		// counter of all nodes associated with syntax rule element-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule element-initializer
		[DataMember (Name = "m_non_assignment_expression")] public non_assignment_expression m_non_assignment_expression { get; private set; }
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_expression_list")] public expression_list m_expression_list { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule element-initializer

		// delegate function (callback) prototype associated with syntax rule element-initializer
		public delegate bool element_initializer_Callback (SyntaxTreeCallbackReason reason, element_initializer.production_kind kind, element_initializer p_element_initializer);

		// event associated with syntax rule element-initializer
		public event element_initializer_Callback element_initializer_Event;

		// event trigger associated with syntax rule element-initializer
		public bool Raise_element_initializer_Event (SyntaxTreeCallbackReason reason, element_initializer.production_kind kind, element_initializer p_element_initializer)
		{
			bool? status = element_initializer_Event?.Invoke (reason, kind, p_element_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule element-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer
		//

		public void Traverse (element_initializer p_element_initializer)
		{
			if (p_element_initializer.isLocked())
				return;
			p_element_initializer.dolock();
			element_initializer.production_kind kind = (element_initializer.production_kind) p_element_initializer.kind;
			p_element_initializer.turn_reset ();
			if (Raise_element_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_element_initializer))
			switch (kind)
			{
				case element_initializer.production_kind.g_element_initializer_1:
					// traverse syntax tree node associated with production
					// element-initializer: non-assignment-expression

					if (Raise_element_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_element_initializer))
						Traverse (p_element_initializer.m_non_assignment_expression);
					p_element_initializer.turn_inc ();
					Raise_element_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_element_initializer);
				break;
				case element_initializer.production_kind.g_element_initializer_2:
					// traverse syntax tree node associated with production
					// element-initializer: '{' expression-list '}'

					if (Raise_element_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_element_initializer))
						Traverse (p_element_initializer.m_expression_list);
					p_element_initializer.turn_inc ();
					Raise_element_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_element_initializer);
				break;
			}
			Raise_element_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_element_initializer);
			p_element_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule element-initializer
		//

		public void TraverseCommon (element_initializer p_element_initializer)
		{
			element_initializer.production_kind kind = (element_initializer.production_kind) p_element_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_element_initializer))
			switch (kind)
			{
				case element_initializer.production_kind.g_element_initializer_1:
					// traverse syntax tree node associated with production
					// element-initializer: non-assignment-expression

						TraverseCommon (p_element_initializer.m_non_assignment_expression);
				break;
				case element_initializer.production_kind.g_element_initializer_2:
					// traverse syntax tree node associated with production
					// element-initializer: '{' expression-list '}'

						TraverseCommon (p_element_initializer.m_lcb);
						TraverseCommon (p_element_initializer.m_expression_list);
						TraverseCommon (p_element_initializer.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_element_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule element-initializer

		//
		// create syntax tree node associated with production
		// element-initializer: non-assignment-expression

		//

		public element_initializer element_initializer_1 (non_assignment_expression p_non_assignment_expression)
		{
			element_initializer p_element_initializer_ref = new element_initializer(p_non_assignment_expression);
			p_non_assignment_expression.parent = p_element_initializer_ref;
			Raise_element_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, element_initializer.production_kind.g_element_initializer_1, p_element_initializer_ref);
			return p_element_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// element-initializer: '{' expression-list '}'

		//

		public element_initializer element_initializer_2 (SyntaxTreeToken p_token, expression_list p_expression_list, SyntaxTreeToken p_token_1)
		{
			element_initializer p_element_initializer_ref = new element_initializer(p_token, p_expression_list, p_token_1);
			p_token.parent = p_element_initializer_ref;
			p_expression_list.parent = p_element_initializer_ref;
			p_token_1.parent = p_element_initializer_ref;
			Raise_element_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, element_initializer.production_kind.g_element_initializer_2, p_element_initializer_ref);
			return p_element_initializer_ref;
		}
		#endregion
	};
}
