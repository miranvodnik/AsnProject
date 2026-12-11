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
	// class associated with syntax rule readonly-optional
	//

	[DataContract]
	public class	readonly_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule readonly-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule readonly-optional
		{
			g_readonly_optional_1 = 1,	// %empty

			g_readonly_optional_2 = 2,	// readonly

		};
		#endregion
		#region production markers associated with the syntax rule readonly-optional

		// markers associated with production: readonly-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: readonly-optional -> readonly

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule readonly-optional

		// Constructor declaration(s) associated with production(s) of syntax rule readonly-optional

		//
		// Constructor associated with the following production(s)
		// readonly-optional -> %empty

		//

		public readonly_optional () : base ((uint) ProductionID._readonly_optional_ID, (uint) production_kind.g_readonly_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// readonly-optional -> readonly

		//

		public readonly_optional (SyntaxTreeToken p_token) : base ((uint) ProductionID._readonly_optional_ID, (uint) production_kind.g_readonly_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_readonly = p_token;
		}

		// Copy constructor

		public readonly_optional (readonly_optional p_readonly_optional) : base (p_readonly_optional.id, p_readonly_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_readonly_optional.appInfo;
			switch ((production_kind) p_readonly_optional.kind)
			{
				case production_kind.g_readonly_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_readonly_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_readonly = (p_readonly_optional.m_readonly != null) ? new SyntaxTreeToken (p_readonly_optional.m_readonly) : null) != null) m_readonly.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "readonly_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new readonly_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_readonly?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule readonly-optional

		// Content changing function(s) associated with production(s) of syntax rule readonly-optional

		//
		// Content changing function associated with following production(s)
		// readonly-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_readonly_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// readonly-optional -> readonly

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_readonly_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_readonly = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule readonly-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_readonly != null) && m_readonly.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule readonly-optional

		//
		// emit production tree node associated with any production of syntax rule readonly-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_readonly_optional_1:
					// emit syntax tree node associated with production
					// readonly-optional: %empty

				break;
				case production_kind.g_readonly_optional_2:
					// emit syntax tree node associated with production
					// readonly-optional: readonly

					s += m_readonly.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule readonly-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "readonly_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_readonly_optional_1:
					// emit syntax tree node associated with production
					// readonly-optional: %empty

				break;
				case production_kind.g_readonly_optional_2:
					// emit syntax tree node associated with production
					// readonly-optional: readonly

					s += "readonly";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule readonly-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule readonly-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			readonly_optional.production_kind kind = (readonly_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case readonly_optional.production_kind.g_readonly_optional_1:
					// traverse syntax tree node associated with production
					// readonly-optional: %empty

				break;
				case readonly_optional.production_kind.g_readonly_optional_2:
					// traverse syntax tree node associated with production
					// readonly-optional: readonly

						m_readonly.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_readonly?.reparent (this);
		}

		//
		// initialize object associated with syntax rule readonly-optional
		//

		public void _init ()
		{
			m_readonly = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule readonly-optional

		// counter of all nodes associated with syntax rule readonly-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule readonly-optional
		[DataMember (Name = "m_readonly")] public SyntaxTreeToken m_readonly { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule readonly-optional

		// delegate function (callback) prototype associated with syntax rule readonly-optional
		public delegate bool readonly_optional_Callback (SyntaxTreeCallbackReason reason, readonly_optional.production_kind kind, readonly_optional p_readonly_optional);

		// event associated with syntax rule readonly-optional
		public event readonly_optional_Callback readonly_optional_Event;

		// event trigger associated with syntax rule readonly-optional
		public bool Raise_readonly_optional_Event (SyntaxTreeCallbackReason reason, readonly_optional.production_kind kind, readonly_optional p_readonly_optional)
		{
			bool? status = readonly_optional_Event?.Invoke (reason, kind, p_readonly_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule readonly-optional
		//
		// traverse syntax tree node associated with any production of syntax rule readonly-optional
		//

		public void Traverse (readonly_optional p_readonly_optional)
		{
			if (p_readonly_optional.isLocked())
				return;
			p_readonly_optional.dolock();
			readonly_optional.production_kind kind = (readonly_optional.production_kind) p_readonly_optional.kind;
			p_readonly_optional.turn_reset ();
			if (Raise_readonly_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_readonly_optional))
			switch (kind)
			{
				case readonly_optional.production_kind.g_readonly_optional_1:
					// traverse syntax tree node associated with production
					// readonly-optional: %empty

				break;
				case readonly_optional.production_kind.g_readonly_optional_2:
					// traverse syntax tree node associated with production
					// readonly-optional: readonly

				break;
			}
			Raise_readonly_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_readonly_optional);
			p_readonly_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule readonly-optional
		//

		public void TraverseCommon (readonly_optional p_readonly_optional)
		{
			readonly_optional.production_kind kind = (readonly_optional.production_kind) p_readonly_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_readonly_optional))
			switch (kind)
			{
				case readonly_optional.production_kind.g_readonly_optional_1:
					// traverse syntax tree node associated with production
					// readonly-optional: %empty

				break;
				case readonly_optional.production_kind.g_readonly_optional_2:
					// traverse syntax tree node associated with production
					// readonly-optional: readonly

						TraverseCommon (p_readonly_optional.m_readonly);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_readonly_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule readonly-optional

		//
		// create syntax tree node associated with production
		// readonly-optional: %empty

		//

		public readonly_optional readonly_optional_1 ()
		{
			readonly_optional p_readonly_optional_ref = new readonly_optional();
			Raise_readonly_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, readonly_optional.production_kind.g_readonly_optional_1, p_readonly_optional_ref);
			return p_readonly_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// readonly-optional: readonly

		//

		public readonly_optional readonly_optional_2 (SyntaxTreeToken p_token)
		{
			readonly_optional p_readonly_optional_ref = new readonly_optional(p_token);
			p_token.parent = p_readonly_optional_ref;
			Raise_readonly_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, readonly_optional.production_kind.g_readonly_optional_2, p_readonly_optional_ref);
			return p_readonly_optional_ref;
		}
		#endregion
	};
}
