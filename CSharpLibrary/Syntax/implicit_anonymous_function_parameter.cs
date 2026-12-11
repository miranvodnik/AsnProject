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
	// class associated with syntax rule implicit-anonymous-function-parameter
	//

	[DataContract]
	public class	implicit_anonymous_function_parameter : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule implicit-anonymous-function-parameter
		public enum production_kind : ushort	// enumerated production(s) of syntax rule implicit-anonymous-function-parameter
		{
			g_implicit_anonymous_function_parameter_1 = 1,	// identifier

		};
		#endregion
		#region production markers associated with the syntax rule implicit-anonymous-function-parameter

		// markers associated with production: implicit-anonymous-function-parameter -> identifier

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule implicit-anonymous-function-parameter

		// Constructor declaration(s) associated with production(s) of syntax rule implicit-anonymous-function-parameter

		//
		// Constructor associated with the following production(s)
		// implicit-anonymous-function-parameter -> identifier

		//

		public implicit_anonymous_function_parameter (identifier p_identifier) : base ((uint) ProductionID._implicit_anonymous_function_parameter_ID, (uint) production_kind.g_implicit_anonymous_function_parameter_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		public implicit_anonymous_function_parameter () { }

		// Copy constructor

		public implicit_anonymous_function_parameter (implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter) : base (p_implicit_anonymous_function_parameter.id, p_implicit_anonymous_function_parameter.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_implicit_anonymous_function_parameter.appInfo;
			switch ((production_kind) p_implicit_anonymous_function_parameter.kind)
			{
				case production_kind.g_implicit_anonymous_function_parameter_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_implicit_anonymous_function_parameter.m_identifier != null) ? new identifier (p_implicit_anonymous_function_parameter.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "implicit_anonymous_function_parameter" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new implicit_anonymous_function_parameter (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule implicit-anonymous-function-parameter

		// Content changing function(s) associated with production(s) of syntax rule implicit-anonymous-function-parameter

		//
		// Content changing function associated with following production(s)
		// implicit-anonymous-function-parameter -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_implicit_anonymous_function_parameter_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule implicit-anonymous-function-parameter
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule implicit-anonymous-function-parameter

		//
		// emit production tree node associated with any production of syntax rule implicit-anonymous-function-parameter
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_implicit_anonymous_function_parameter_1:
					// emit syntax tree node associated with production
					// implicit-anonymous-function-parameter: identifier

					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule implicit-anonymous-function-parameter
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "implicit_anonymous_function_parameter (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_implicit_anonymous_function_parameter_1:
					// emit syntax tree node associated with production
					// implicit-anonymous-function-parameter: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule implicit-anonymous-function-parameter

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule implicit-anonymous-function-parameter with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			implicit_anonymous_function_parameter.production_kind kind = (implicit_anonymous_function_parameter.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case implicit_anonymous_function_parameter.production_kind.g_implicit_anonymous_function_parameter_1:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-parameter: identifier

						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule implicit-anonymous-function-parameter
		//

		public void _init ()
		{
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule implicit-anonymous-function-parameter

		// counter of all nodes associated with syntax rule implicit-anonymous-function-parameter
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule implicit-anonymous-function-parameter
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule implicit-anonymous-function-parameter

		// delegate function (callback) prototype associated with syntax rule implicit-anonymous-function-parameter
		public delegate bool implicit_anonymous_function_parameter_Callback (SyntaxTreeCallbackReason reason, implicit_anonymous_function_parameter.production_kind kind, implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter);

		// event associated with syntax rule implicit-anonymous-function-parameter
		public event implicit_anonymous_function_parameter_Callback implicit_anonymous_function_parameter_Event;

		// event trigger associated with syntax rule implicit-anonymous-function-parameter
		public bool Raise_implicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason reason, implicit_anonymous_function_parameter.production_kind kind, implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter)
		{
			bool? status = implicit_anonymous_function_parameter_Event?.Invoke (reason, kind, p_implicit_anonymous_function_parameter);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule implicit-anonymous-function-parameter
		//
		// traverse syntax tree node associated with any production of syntax rule implicit-anonymous-function-parameter
		//

		public void Traverse (implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter)
		{
			if (p_implicit_anonymous_function_parameter.isLocked())
				return;
			p_implicit_anonymous_function_parameter.dolock();
			implicit_anonymous_function_parameter.production_kind kind = (implicit_anonymous_function_parameter.production_kind) p_implicit_anonymous_function_parameter.kind;
			p_implicit_anonymous_function_parameter.turn_reset ();
			if (Raise_implicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_implicit_anonymous_function_parameter))
			switch (kind)
			{
				case implicit_anonymous_function_parameter.production_kind.g_implicit_anonymous_function_parameter_1:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-parameter: identifier

					if (Raise_implicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_implicit_anonymous_function_parameter))
						Traverse (p_implicit_anonymous_function_parameter.m_identifier);
					p_implicit_anonymous_function_parameter.turn_inc ();
					Raise_implicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_implicit_anonymous_function_parameter);
				break;
			}
			Raise_implicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_implicit_anonymous_function_parameter);
			p_implicit_anonymous_function_parameter.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule implicit-anonymous-function-parameter
		//

		public void TraverseCommon (implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter)
		{
			implicit_anonymous_function_parameter.production_kind kind = (implicit_anonymous_function_parameter.production_kind) p_implicit_anonymous_function_parameter.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_implicit_anonymous_function_parameter))
			switch (kind)
			{
				case implicit_anonymous_function_parameter.production_kind.g_implicit_anonymous_function_parameter_1:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-parameter: identifier

						TraverseCommon (p_implicit_anonymous_function_parameter.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_implicit_anonymous_function_parameter);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule implicit-anonymous-function-parameter

		//
		// create syntax tree node associated with production
		// implicit-anonymous-function-parameter: identifier

		//

		public implicit_anonymous_function_parameter implicit_anonymous_function_parameter_1 (identifier p_identifier)
		{
			implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter_ref = new implicit_anonymous_function_parameter(p_identifier);
			p_identifier.parent = p_implicit_anonymous_function_parameter_ref;
			Raise_implicit_anonymous_function_parameter_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, implicit_anonymous_function_parameter.production_kind.g_implicit_anonymous_function_parameter_1, p_implicit_anonymous_function_parameter_ref);
			return p_implicit_anonymous_function_parameter_ref;
		}
		#endregion
	};
}
