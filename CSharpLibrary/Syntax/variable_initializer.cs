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
	// class associated with syntax rule variable-initializer
	//

	[DataContract]
	public class	variable_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variable-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variable-initializer
		{
			g_variable_initializer_1 = 1,	// expression

			g_variable_initializer_2 = 2,	// array-initializer

		};
		#endregion
		#region production markers associated with the syntax rule variable-initializer

		// markers associated with production: variable-initializer -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: variable-initializer -> array-initializer

		public enum production_marker_2 : ushort
		{
			m_array_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variable-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule variable-initializer

		//
		// Constructor associated with the following production(s)
		// variable-initializer -> expression

		//

		public variable_initializer (expression p_expression) : base ((uint) ProductionID._variable_initializer_ID, (uint) production_kind.g_variable_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		//
		// Constructor associated with the following production(s)
		// variable-initializer -> array-initializer

		//

		public variable_initializer (array_initializer p_array_initializer) : base ((uint) ProductionID._variable_initializer_ID, (uint) production_kind.g_variable_initializer_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_array_initializer = p_array_initializer;
		}

		public variable_initializer () { }

		// Copy constructor

		public variable_initializer (variable_initializer p_variable_initializer) : base (p_variable_initializer.id, p_variable_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variable_initializer.appInfo;
			switch ((production_kind) p_variable_initializer.kind)
			{
				case production_kind.g_variable_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_variable_initializer.m_expression != null) ? new expression (p_variable_initializer.m_expression) : null) != null) m_expression.parent = this;
					break;
				case production_kind.g_variable_initializer_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_array_initializer = (p_variable_initializer.m_array_initializer != null) ? new array_initializer (p_variable_initializer.m_array_initializer) : null) != null) m_array_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variable_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variable_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();
			m_array_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variable-initializer

		// Content changing function(s) associated with production(s) of syntax rule variable-initializer

		//
		// Content changing function associated with following production(s)
		// variable-initializer -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variable-initializer -> array-initializer

		//

		public void change(array_initializer p_array_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_initializer_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_array_initializer = p_array_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variable-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_array_initializer != null) && m_array_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variable-initializer

		//
		// emit production tree node associated with any production of syntax rule variable-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variable_initializer_1:
					// emit syntax tree node associated with production
					// variable-initializer: expression

					s += m_expression.Emit (depth - 1);
				break;
				case production_kind.g_variable_initializer_2:
					// emit syntax tree node associated with production
					// variable-initializer: array-initializer

					s += m_array_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variable-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variable_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variable_initializer_1:
					// emit syntax tree node associated with production
					// variable-initializer: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_variable_initializer_2:
					// emit syntax tree node associated with production
					// variable-initializer: array-initializer

					s += m_array_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variable-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variable_initializer.production_kind kind = (variable_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variable_initializer.production_kind.g_variable_initializer_1:
					// traverse syntax tree node associated with production
					// variable-initializer: expression

						m_expression.Visit (visitor, appData);
				break;
				case variable_initializer.production_kind.g_variable_initializer_2:
					// traverse syntax tree node associated with production
					// variable-initializer: array-initializer

						m_array_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
			m_array_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variable-initializer
		//

		public void _init ()
		{
			m_expression = null;
			m_array_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variable-initializer

		// counter of all nodes associated with syntax rule variable-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variable-initializer
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_array_initializer")] public array_initializer m_array_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variable-initializer

		// delegate function (callback) prototype associated with syntax rule variable-initializer
		public delegate bool variable_initializer_Callback (SyntaxTreeCallbackReason reason, variable_initializer.production_kind kind, variable_initializer p_variable_initializer);

		// event associated with syntax rule variable-initializer
		public event variable_initializer_Callback variable_initializer_Event;

		// event trigger associated with syntax rule variable-initializer
		public bool Raise_variable_initializer_Event (SyntaxTreeCallbackReason reason, variable_initializer.production_kind kind, variable_initializer p_variable_initializer)
		{
			bool? status = variable_initializer_Event?.Invoke (reason, kind, p_variable_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variable-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer
		//

		public void Traverse (variable_initializer p_variable_initializer)
		{
			if (p_variable_initializer.isLocked())
				return;
			p_variable_initializer.dolock();
			variable_initializer.production_kind kind = (variable_initializer.production_kind) p_variable_initializer.kind;
			p_variable_initializer.turn_reset ();
			if (Raise_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variable_initializer))
			switch (kind)
			{
				case variable_initializer.production_kind.g_variable_initializer_1:
					// traverse syntax tree node associated with production
					// variable-initializer: expression

					if (Raise_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_initializer))
						Traverse (p_variable_initializer.m_expression);
					p_variable_initializer.turn_inc ();
					Raise_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_initializer);
				break;
				case variable_initializer.production_kind.g_variable_initializer_2:
					// traverse syntax tree node associated with production
					// variable-initializer: array-initializer

					if (Raise_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_initializer))
						Traverse (p_variable_initializer.m_array_initializer);
					p_variable_initializer.turn_inc ();
					Raise_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_initializer);
				break;
			}
			Raise_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variable_initializer);
			p_variable_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variable-initializer
		//

		public void TraverseCommon (variable_initializer p_variable_initializer)
		{
			variable_initializer.production_kind kind = (variable_initializer.production_kind) p_variable_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variable_initializer))
			switch (kind)
			{
				case variable_initializer.production_kind.g_variable_initializer_1:
					// traverse syntax tree node associated with production
					// variable-initializer: expression

						TraverseCommon (p_variable_initializer.m_expression);
				break;
				case variable_initializer.production_kind.g_variable_initializer_2:
					// traverse syntax tree node associated with production
					// variable-initializer: array-initializer

						TraverseCommon (p_variable_initializer.m_array_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variable_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variable-initializer

		//
		// create syntax tree node associated with production
		// variable-initializer: expression

		//

		public variable_initializer variable_initializer_1 (expression p_expression)
		{
			variable_initializer p_variable_initializer_ref = new variable_initializer(p_expression);
			p_expression.parent = p_variable_initializer_ref;
			Raise_variable_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_initializer.production_kind.g_variable_initializer_1, p_variable_initializer_ref);
			return p_variable_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// variable-initializer: array-initializer

		//

		public variable_initializer variable_initializer_2 (array_initializer p_array_initializer)
		{
			variable_initializer p_variable_initializer_ref = new variable_initializer(p_array_initializer);
			p_array_initializer.parent = p_variable_initializer_ref;
			Raise_variable_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_initializer.production_kind.g_variable_initializer_2, p_variable_initializer_ref);
			return p_variable_initializer_ref;
		}
		#endregion
	};
}
