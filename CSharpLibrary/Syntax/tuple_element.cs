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
	// class associated with syntax rule tuple-element
	//

	[DataContract]
	public class	tuple_element : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule tuple-element
		public enum production_kind : ushort	// enumerated production(s) of syntax rule tuple-element
		{
			g_tuple_element_1 = 1,	// tuple-element-ref-optional expression

		};
		#endregion
		#region production markers associated with the syntax rule tuple-element

		// markers associated with production: tuple-element -> tuple-element-ref-optional expression

		public enum production_marker_1 : ushort
		{
			m_tuple_element_ref_optional,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule tuple-element

		// Constructor declaration(s) associated with production(s) of syntax rule tuple-element

		//
		// Constructor associated with the following production(s)
		// tuple-element -> tuple-element-ref-optional expression

		//

		public tuple_element (tuple_element_ref_optional p_tuple_element_ref_optional, expression p_expression) : base ((uint) ProductionID._tuple_element_ID, (uint) production_kind.g_tuple_element_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_tuple_element_ref_optional = p_tuple_element_ref_optional;
			children[1] = m_expression = p_expression;
		}

		public tuple_element () { }

		// Copy constructor

		public tuple_element (tuple_element p_tuple_element) : base (p_tuple_element.id, p_tuple_element.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_tuple_element.appInfo;
			switch ((production_kind) p_tuple_element.kind)
			{
				case production_kind.g_tuple_element_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_tuple_element_ref_optional = (p_tuple_element.m_tuple_element_ref_optional != null) ? new tuple_element_ref_optional (p_tuple_element.m_tuple_element_ref_optional) : null) != null) m_tuple_element_ref_optional.parent = this;
					if ((children [1] = m_expression = (p_tuple_element.m_expression != null) ? new expression (p_tuple_element.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "tuple_element" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new tuple_element (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_tuple_element_ref_optional?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule tuple-element

		// Content changing function(s) associated with production(s) of syntax rule tuple-element

		//
		// Content changing function associated with following production(s)
		// tuple-element -> tuple-element-ref-optional expression

		//

		public void change(tuple_element_ref_optional p_tuple_element_ref_optional, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_element_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_tuple_element_ref_optional = p_tuple_element_ref_optional;
			children [1] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule tuple-element
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_tuple_element_ref_optional != null) && m_tuple_element_ref_optional.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule tuple-element

		//
		// emit production tree node associated with any production of syntax rule tuple-element
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_tuple_element_1:
					// emit syntax tree node associated with production
					// tuple-element: tuple-element-ref-optional expression

					s += m_tuple_element_ref_optional.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule tuple-element
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "tuple_element (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_tuple_element_1:
					// emit syntax tree node associated with production
					// tuple-element: tuple-element-ref-optional expression

					s += m_tuple_element_ref_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule tuple-element

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			tuple_element.production_kind kind = (tuple_element.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case tuple_element.production_kind.g_tuple_element_1:
					// traverse syntax tree node associated with production
					// tuple-element: tuple-element-ref-optional expression

						m_tuple_element_ref_optional.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_tuple_element_ref_optional?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule tuple-element
		//

		public void _init ()
		{
			m_tuple_element_ref_optional = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule tuple-element

		// counter of all nodes associated with syntax rule tuple-element
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule tuple-element
		[DataMember (Name = "m_tuple_element_ref_optional")] public tuple_element_ref_optional m_tuple_element_ref_optional { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule tuple-element

		// delegate function (callback) prototype associated with syntax rule tuple-element
		public delegate bool tuple_element_Callback (SyntaxTreeCallbackReason reason, tuple_element.production_kind kind, tuple_element p_tuple_element);

		// event associated with syntax rule tuple-element
		public event tuple_element_Callback tuple_element_Event;

		// event trigger associated with syntax rule tuple-element
		public bool Raise_tuple_element_Event (SyntaxTreeCallbackReason reason, tuple_element.production_kind kind, tuple_element p_tuple_element)
		{
			bool? status = tuple_element_Event?.Invoke (reason, kind, p_tuple_element);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule tuple-element
		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element
		//

		public void Traverse (tuple_element p_tuple_element)
		{
			if (p_tuple_element.isLocked())
				return;
			p_tuple_element.dolock();
			tuple_element.production_kind kind = (tuple_element.production_kind) p_tuple_element.kind;
			p_tuple_element.turn_reset ();
			if (Raise_tuple_element_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_tuple_element))
			switch (kind)
			{
				case tuple_element.production_kind.g_tuple_element_1:
					// traverse syntax tree node associated with production
					// tuple-element: tuple-element-ref-optional expression

					if (Raise_tuple_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_element))
						Traverse (p_tuple_element.m_tuple_element_ref_optional);
					p_tuple_element.turn_inc ();
					if (Raise_tuple_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_element))
						Traverse (p_tuple_element.m_expression);
					p_tuple_element.turn_inc ();
					Raise_tuple_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_element);
				break;
			}
			Raise_tuple_element_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_tuple_element);
			p_tuple_element.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element
		//

		public void TraverseCommon (tuple_element p_tuple_element)
		{
			tuple_element.production_kind kind = (tuple_element.production_kind) p_tuple_element.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_tuple_element))
			switch (kind)
			{
				case tuple_element.production_kind.g_tuple_element_1:
					// traverse syntax tree node associated with production
					// tuple-element: tuple-element-ref-optional expression

						TraverseCommon (p_tuple_element.m_tuple_element_ref_optional);
						TraverseCommon (p_tuple_element.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_tuple_element);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule tuple-element

		//
		// create syntax tree node associated with production
		// tuple-element: tuple-element-ref-optional expression

		//

		public tuple_element tuple_element_1 (tuple_element_ref_optional p_tuple_element_ref_optional, expression p_expression)
		{
			tuple_element p_tuple_element_ref = new tuple_element(p_tuple_element_ref_optional, p_expression);
			p_tuple_element_ref_optional.parent = p_tuple_element_ref;
			p_expression.parent = p_tuple_element_ref;
			Raise_tuple_element_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_element.production_kind.g_tuple_element_1, p_tuple_element_ref);
			return p_tuple_element_ref;
		}
		#endregion
	};
}
