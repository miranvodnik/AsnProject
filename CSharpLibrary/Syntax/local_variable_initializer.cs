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
	// class associated with syntax rule local-variable-initializer
	//

	[DataContract]
	public class	local_variable_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-variable-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-variable-initializer
		{
			g_local_variable_initializer_1 = 1,	// expression

			g_local_variable_initializer_2 = 2,	// ref variable-reference

			g_local_variable_initializer_3 = 3,	// array-initializer

		};
		#endregion
		#region production markers associated with the syntax rule local-variable-initializer

		// markers associated with production: local-variable-initializer -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: local-variable-initializer -> ref variable-reference

		public enum production_marker_2 : ushort
		{
			m_variable_reference,
			final
		};

		// markers associated with production: local-variable-initializer -> array-initializer

		public enum production_marker_3 : ushort
		{
			m_array_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-variable-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule local-variable-initializer

		//
		// Constructor associated with the following production(s)
		// local-variable-initializer -> expression

		//

		public local_variable_initializer (expression p_expression) : base ((uint) ProductionID._local_variable_initializer_ID, (uint) production_kind.g_local_variable_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		//
		// Constructor associated with the following production(s)
		// local-variable-initializer -> ref variable-reference

		//

		public local_variable_initializer (SyntaxTreeToken p_token, variable_reference p_variable_reference) : base ((uint) ProductionID._local_variable_initializer_ID, (uint) production_kind.g_local_variable_initializer_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_ref = p_token;
			children[1] = m_variable_reference = p_variable_reference;
		}

		//
		// Constructor associated with the following production(s)
		// local-variable-initializer -> array-initializer

		//

		public local_variable_initializer (array_initializer p_array_initializer) : base ((uint) ProductionID._local_variable_initializer_ID, (uint) production_kind.g_local_variable_initializer_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_array_initializer = p_array_initializer;
		}

		public local_variable_initializer () { }

		// Copy constructor

		public local_variable_initializer (local_variable_initializer p_local_variable_initializer) : base (p_local_variable_initializer.id, p_local_variable_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_variable_initializer.appInfo;
			switch ((production_kind) p_local_variable_initializer.kind)
			{
				case production_kind.g_local_variable_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_local_variable_initializer.m_expression != null) ? new expression (p_local_variable_initializer.m_expression) : null) != null) m_expression.parent = this;
					break;
				case production_kind.g_local_variable_initializer_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_ref = (p_local_variable_initializer.m_ref != null) ? new SyntaxTreeToken (p_local_variable_initializer.m_ref) : null) != null) m_ref.parent = this;
					if ((children [1] = m_variable_reference = (p_local_variable_initializer.m_variable_reference != null) ? new variable_reference (p_local_variable_initializer.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					break;
				case production_kind.g_local_variable_initializer_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_array_initializer = (p_local_variable_initializer.m_array_initializer != null) ? new array_initializer (p_local_variable_initializer.m_array_initializer) : null) != null) m_array_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_variable_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_variable_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();
			m_ref?.Dispose ();
			m_variable_reference?.Dispose ();
			m_array_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-variable-initializer

		// Content changing function(s) associated with production(s) of syntax rule local-variable-initializer

		//
		// Content changing function associated with following production(s)
		// local-variable-initializer -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// local-variable-initializer -> ref variable-reference

		//

		public void change(SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_initializer_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_ref = p_token;
			children [1] = m_variable_reference = p_variable_reference;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// local-variable-initializer -> array-initializer

		//

		public void change(array_initializer p_array_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_variable_initializer_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_array_initializer = p_array_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-variable-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_variable_reference != null) && m_variable_reference.checkInclusion (element) ||
				(m_array_initializer != null) && m_array_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-variable-initializer

		//
		// emit production tree node associated with any production of syntax rule local-variable-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_local_variable_initializer_1:
					// emit syntax tree node associated with production
					// local-variable-initializer: expression

					s += m_expression.Emit (depth - 1);
				break;
				case production_kind.g_local_variable_initializer_2:
					// emit syntax tree node associated with production
					// local-variable-initializer: ref variable-reference

					s += m_ref.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
				break;
				case production_kind.g_local_variable_initializer_3:
					// emit syntax tree node associated with production
					// local-variable-initializer: array-initializer

					s += m_array_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-variable-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "local_variable_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_local_variable_initializer_1:
					// emit syntax tree node associated with production
					// local-variable-initializer: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_local_variable_initializer_2:
					// emit syntax tree node associated with production
					// local-variable-initializer: ref variable-reference

					s += "ref";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_local_variable_initializer_3:
					// emit syntax tree node associated with production
					// local-variable-initializer: array-initializer

					s += m_array_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-variable-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			local_variable_initializer.production_kind kind = (local_variable_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case local_variable_initializer.production_kind.g_local_variable_initializer_1:
					// traverse syntax tree node associated with production
					// local-variable-initializer: expression

						m_expression.Visit (visitor, appData);
				break;
				case local_variable_initializer.production_kind.g_local_variable_initializer_2:
					// traverse syntax tree node associated with production
					// local-variable-initializer: ref variable-reference

						m_ref.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
				break;
				case local_variable_initializer.production_kind.g_local_variable_initializer_3:
					// traverse syntax tree node associated with production
					// local-variable-initializer: array-initializer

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
			m_ref?.reparent (this);
			m_variable_reference?.reparent (this);
			m_array_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule local-variable-initializer
		//

		public void _init ()
		{
			m_expression = null;
			m_ref = null;
			m_variable_reference = null;
			m_array_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-variable-initializer

		// counter of all nodes associated with syntax rule local-variable-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-variable-initializer
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_variable_reference")] public variable_reference m_variable_reference { get; private set; }
		[DataMember (Name = "m_array_initializer")] public array_initializer m_array_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-variable-initializer

		// delegate function (callback) prototype associated with syntax rule local-variable-initializer
		public delegate bool local_variable_initializer_Callback (SyntaxTreeCallbackReason reason, local_variable_initializer.production_kind kind, local_variable_initializer p_local_variable_initializer);

		// event associated with syntax rule local-variable-initializer
		public event local_variable_initializer_Callback local_variable_initializer_Event;

		// event trigger associated with syntax rule local-variable-initializer
		public bool Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason reason, local_variable_initializer.production_kind kind, local_variable_initializer p_local_variable_initializer)
		{
			bool? status = local_variable_initializer_Event?.Invoke (reason, kind, p_local_variable_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-variable-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-initializer
		//

		public void Traverse (local_variable_initializer p_local_variable_initializer)
		{
			if (p_local_variable_initializer.isLocked())
				return;
			p_local_variable_initializer.dolock();
			local_variable_initializer.production_kind kind = (local_variable_initializer.production_kind) p_local_variable_initializer.kind;
			p_local_variable_initializer.turn_reset ();
			if (Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_local_variable_initializer))
			switch (kind)
			{
				case local_variable_initializer.production_kind.g_local_variable_initializer_1:
					// traverse syntax tree node associated with production
					// local-variable-initializer: expression

					if (Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_initializer))
						Traverse (p_local_variable_initializer.m_expression);
					p_local_variable_initializer.turn_inc ();
					Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_initializer);
				break;
				case local_variable_initializer.production_kind.g_local_variable_initializer_2:
					// traverse syntax tree node associated with production
					// local-variable-initializer: ref variable-reference

					if (Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_initializer))
						Traverse (p_local_variable_initializer.m_variable_reference);
					p_local_variable_initializer.turn_inc ();
					Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_initializer);
				break;
				case local_variable_initializer.production_kind.g_local_variable_initializer_3:
					// traverse syntax tree node associated with production
					// local-variable-initializer: array-initializer

					if (Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_initializer))
						Traverse (p_local_variable_initializer.m_array_initializer);
					p_local_variable_initializer.turn_inc ();
					Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_variable_initializer);
				break;
			}
			Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_local_variable_initializer);
			p_local_variable_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-variable-initializer
		//

		public void TraverseCommon (local_variable_initializer p_local_variable_initializer)
		{
			local_variable_initializer.production_kind kind = (local_variable_initializer.production_kind) p_local_variable_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_local_variable_initializer))
			switch (kind)
			{
				case local_variable_initializer.production_kind.g_local_variable_initializer_1:
					// traverse syntax tree node associated with production
					// local-variable-initializer: expression

						TraverseCommon (p_local_variable_initializer.m_expression);
				break;
				case local_variable_initializer.production_kind.g_local_variable_initializer_2:
					// traverse syntax tree node associated with production
					// local-variable-initializer: ref variable-reference

						TraverseCommon (p_local_variable_initializer.m_ref);
						TraverseCommon (p_local_variable_initializer.m_variable_reference);
				break;
				case local_variable_initializer.production_kind.g_local_variable_initializer_3:
					// traverse syntax tree node associated with production
					// local-variable-initializer: array-initializer

						TraverseCommon (p_local_variable_initializer.m_array_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_local_variable_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-variable-initializer

		//
		// create syntax tree node associated with production
		// local-variable-initializer: expression

		//

		public local_variable_initializer local_variable_initializer_1 (expression p_expression)
		{
			local_variable_initializer p_local_variable_initializer_ref = new local_variable_initializer(p_expression);
			p_expression.parent = p_local_variable_initializer_ref;
			Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_initializer.production_kind.g_local_variable_initializer_1, p_local_variable_initializer_ref);
			return p_local_variable_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// local-variable-initializer: ref variable-reference

		//

		public local_variable_initializer local_variable_initializer_2 (SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			local_variable_initializer p_local_variable_initializer_ref = new local_variable_initializer(p_token, p_variable_reference);
			p_token.parent = p_local_variable_initializer_ref;
			p_variable_reference.parent = p_local_variable_initializer_ref;
			Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_initializer.production_kind.g_local_variable_initializer_2, p_local_variable_initializer_ref);
			return p_local_variable_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// local-variable-initializer: array-initializer

		//

		public local_variable_initializer local_variable_initializer_3 (array_initializer p_array_initializer)
		{
			local_variable_initializer p_local_variable_initializer_ref = new local_variable_initializer(p_array_initializer);
			p_array_initializer.parent = p_local_variable_initializer_ref;
			Raise_local_variable_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_variable_initializer.production_kind.g_local_variable_initializer_3, p_local_variable_initializer_ref);
			return p_local_variable_initializer_ref;
		}
		#endregion
	};
}
