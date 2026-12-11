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
	// class associated with syntax rule constructor-initializer-optional
	//

	[DataContract]
	public class	constructor_initializer_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-initializer-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-initializer-optional
		{
			g_constructor_initializer_optional_1 = 1,	// %empty

			g_constructor_initializer_optional_2 = 2,	// constructor-initializer

		};
		#endregion
		#region production markers associated with the syntax rule constructor-initializer-optional

		// markers associated with production: constructor-initializer-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: constructor-initializer-optional -> constructor-initializer

		public enum production_marker_2 : ushort
		{
			m_constructor_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-initializer-optional

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-initializer-optional

		//
		// Constructor associated with the following production(s)
		// constructor-initializer-optional -> %empty

		//

		public constructor_initializer_optional () : base ((uint) ProductionID._constructor_initializer_optional_ID, (uint) production_kind.g_constructor_initializer_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// constructor-initializer-optional -> constructor-initializer

		//

		public constructor_initializer_optional (constructor_initializer p_constructor_initializer) : base ((uint) ProductionID._constructor_initializer_optional_ID, (uint) production_kind.g_constructor_initializer_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constructor_initializer = p_constructor_initializer;
		}

		// Copy constructor

		public constructor_initializer_optional (constructor_initializer_optional p_constructor_initializer_optional) : base (p_constructor_initializer_optional.id, p_constructor_initializer_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_initializer_optional.appInfo;
			switch ((production_kind) p_constructor_initializer_optional.kind)
			{
				case production_kind.g_constructor_initializer_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_constructor_initializer_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constructor_initializer = (p_constructor_initializer_optional.m_constructor_initializer != null) ? new constructor_initializer (p_constructor_initializer_optional.m_constructor_initializer) : null) != null) m_constructor_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_initializer_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_initializer_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_constructor_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-initializer-optional

		// Content changing function(s) associated with production(s) of syntax rule constructor-initializer-optional

		//
		// Content changing function associated with following production(s)
		// constructor-initializer-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_initializer_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constructor-initializer-optional -> constructor-initializer

		//

		public void change(constructor_initializer p_constructor_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_initializer_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constructor_initializer = p_constructor_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-initializer-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_constructor_initializer != null) && m_constructor_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-initializer-optional

		//
		// emit production tree node associated with any production of syntax rule constructor-initializer-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constructor_initializer_optional_1:
					// emit syntax tree node associated with production
					// constructor-initializer-optional: %empty

				break;
				case production_kind.g_constructor_initializer_optional_2:
					// emit syntax tree node associated with production
					// constructor-initializer-optional: constructor-initializer

					s += m_constructor_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-initializer-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constructor_initializer_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constructor_initializer_optional_1:
					// emit syntax tree node associated with production
					// constructor-initializer-optional: %empty

				break;
				case production_kind.g_constructor_initializer_optional_2:
					// emit syntax tree node associated with production
					// constructor-initializer-optional: constructor-initializer

					s += m_constructor_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-initializer-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-initializer-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constructor_initializer_optional.production_kind kind = (constructor_initializer_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constructor_initializer_optional.production_kind.g_constructor_initializer_optional_1:
					// traverse syntax tree node associated with production
					// constructor-initializer-optional: %empty

				break;
				case constructor_initializer_optional.production_kind.g_constructor_initializer_optional_2:
					// traverse syntax tree node associated with production
					// constructor-initializer-optional: constructor-initializer

						m_constructor_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_constructor_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constructor-initializer-optional
		//

		public void _init ()
		{
			m_constructor_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-initializer-optional

		// counter of all nodes associated with syntax rule constructor-initializer-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-initializer-optional
		[DataMember (Name = "m_constructor_initializer")] public constructor_initializer m_constructor_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-initializer-optional

		// delegate function (callback) prototype associated with syntax rule constructor-initializer-optional
		public delegate bool constructor_initializer_optional_Callback (SyntaxTreeCallbackReason reason, constructor_initializer_optional.production_kind kind, constructor_initializer_optional p_constructor_initializer_optional);

		// event associated with syntax rule constructor-initializer-optional
		public event constructor_initializer_optional_Callback constructor_initializer_optional_Event;

		// event trigger associated with syntax rule constructor-initializer-optional
		public bool Raise_constructor_initializer_optional_Event (SyntaxTreeCallbackReason reason, constructor_initializer_optional.production_kind kind, constructor_initializer_optional p_constructor_initializer_optional)
		{
			bool? status = constructor_initializer_optional_Event?.Invoke (reason, kind, p_constructor_initializer_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-initializer-optional
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-initializer-optional
		//

		public void Traverse (constructor_initializer_optional p_constructor_initializer_optional)
		{
			if (p_constructor_initializer_optional.isLocked())
				return;
			p_constructor_initializer_optional.dolock();
			constructor_initializer_optional.production_kind kind = (constructor_initializer_optional.production_kind) p_constructor_initializer_optional.kind;
			p_constructor_initializer_optional.turn_reset ();
			if (Raise_constructor_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constructor_initializer_optional))
			switch (kind)
			{
				case constructor_initializer_optional.production_kind.g_constructor_initializer_optional_1:
					// traverse syntax tree node associated with production
					// constructor-initializer-optional: %empty

				break;
				case constructor_initializer_optional.production_kind.g_constructor_initializer_optional_2:
					// traverse syntax tree node associated with production
					// constructor-initializer-optional: constructor-initializer

					if (Raise_constructor_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_initializer_optional))
						Traverse (p_constructor_initializer_optional.m_constructor_initializer);
					p_constructor_initializer_optional.turn_inc ();
					Raise_constructor_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_initializer_optional);
				break;
			}
			Raise_constructor_initializer_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constructor_initializer_optional);
			p_constructor_initializer_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-initializer-optional
		//

		public void TraverseCommon (constructor_initializer_optional p_constructor_initializer_optional)
		{
			constructor_initializer_optional.production_kind kind = (constructor_initializer_optional.production_kind) p_constructor_initializer_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constructor_initializer_optional))
			switch (kind)
			{
				case constructor_initializer_optional.production_kind.g_constructor_initializer_optional_1:
					// traverse syntax tree node associated with production
					// constructor-initializer-optional: %empty

				break;
				case constructor_initializer_optional.production_kind.g_constructor_initializer_optional_2:
					// traverse syntax tree node associated with production
					// constructor-initializer-optional: constructor-initializer

						TraverseCommon (p_constructor_initializer_optional.m_constructor_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constructor_initializer_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-initializer-optional

		//
		// create syntax tree node associated with production
		// constructor-initializer-optional: %empty

		//

		public constructor_initializer_optional constructor_initializer_optional_1 ()
		{
			constructor_initializer_optional p_constructor_initializer_optional_ref = new constructor_initializer_optional();
			Raise_constructor_initializer_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_initializer_optional.production_kind.g_constructor_initializer_optional_1, p_constructor_initializer_optional_ref);
			return p_constructor_initializer_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-initializer-optional: constructor-initializer

		//

		public constructor_initializer_optional constructor_initializer_optional_2 (constructor_initializer p_constructor_initializer)
		{
			constructor_initializer_optional p_constructor_initializer_optional_ref = new constructor_initializer_optional(p_constructor_initializer);
			p_constructor_initializer.parent = p_constructor_initializer_optional_ref;
			Raise_constructor_initializer_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_initializer_optional.production_kind.g_constructor_initializer_optional_2, p_constructor_initializer_optional_ref);
			return p_constructor_initializer_optional_ref;
		}
		#endregion
	};
}
