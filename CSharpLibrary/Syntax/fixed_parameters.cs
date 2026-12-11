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
	// class associated with syntax rule fixed-parameters
	//

	[DataContract]
	public class	fixed_parameters : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-parameters
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-parameters
		{
			g_fixed_parameters_1 = 1,	// fixed-parameter

			g_fixed_parameters_2 = 2,	// fixed-parameters ',' fixed-parameter Left

		};
		#endregion
		#region production markers associated with the syntax rule fixed-parameters

		// markers associated with production: fixed-parameters -> fixed-parameter

		public enum production_marker_1 : ushort
		{
			m_fixed_parameter,
			final
		};

		// markers associated with production: fixed-parameters -> fixed-parameters ',' fixed-parameter Left

		public enum production_marker_2 : ushort
		{
			m_fixed_parameters,
			m_fixed_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-parameters

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-parameters

		//
		// Constructor associated with the following production(s)
		// fixed-parameters -> fixed-parameter

		//

		public fixed_parameters (fixed_parameter p_fixed_parameter) : base ((uint) ProductionID._fixed_parameters_ID, (uint) production_kind.g_fixed_parameters_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_fixed_parameter = p_fixed_parameter;
		}

		//
		// Constructor associated with the following production(s)
		// fixed-parameters -> fixed-parameters ',' fixed-parameter Left

		//

		public fixed_parameters (fixed_parameters p_fixed_parameters, SyntaxTreeToken p_token, fixed_parameter p_fixed_parameter) : base ((uint) ProductionID._fixed_parameters_ID, (uint) production_kind.g_fixed_parameters_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_fixed_parameters = p_fixed_parameters;
			children[1] = m_comma = p_token;
			children[2] = m_fixed_parameter = p_fixed_parameter;
		}

		public fixed_parameters () { }

		// Copy constructor

		public fixed_parameters (fixed_parameters p_fixed_parameters) : base (p_fixed_parameters.id, p_fixed_parameters.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_parameters.appInfo;
			switch ((production_kind) p_fixed_parameters.kind)
			{
				case production_kind.g_fixed_parameters_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_fixed_parameter = (p_fixed_parameters.m_fixed_parameter != null) ? new fixed_parameter (p_fixed_parameters.m_fixed_parameter) : null) != null) m_fixed_parameter.parent = this;
					break;
				case production_kind.g_fixed_parameters_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_fixed_parameters = (p_fixed_parameters.m_fixed_parameters != null) ? new fixed_parameters (p_fixed_parameters.m_fixed_parameters) : null) != null) m_fixed_parameters.parent = this;
					if ((children [1] = m_comma = (p_fixed_parameters.m_comma != null) ? new SyntaxTreeToken (p_fixed_parameters.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_fixed_parameter = (p_fixed_parameters.m_fixed_parameter != null) ? new fixed_parameter (p_fixed_parameters.m_fixed_parameter) : null) != null) m_fixed_parameter.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_parameters" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_parameters (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_fixed_parameter?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-parameters

		// Content changing function(s) associated with production(s) of syntax rule fixed-parameters

		//
		// Content changing function associated with following production(s)
		// fixed-parameters -> fixed-parameter

		//

		public void change(fixed_parameter p_fixed_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_parameters_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_fixed_parameter = p_fixed_parameter;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// fixed-parameters -> fixed-parameters ',' fixed-parameter Left

		//

		public void change(fixed_parameters p_fixed_parameters, SyntaxTreeToken p_token, fixed_parameter p_fixed_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_fixed_parameters_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_fixed_parameters = p_fixed_parameters;
			children [1] = m_comma = p_token;
			children [2] = m_fixed_parameter = p_fixed_parameter;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-parameters
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_fixed_parameter != null) && node.m_fixed_parameter.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-parameters

		//
		// emit production tree node associated with any production of syntax rule fixed-parameters
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_parameters_1:
						// emit syntax tree node associated with production
						// fixed-parameters: fixed-parameter

						s += " " + node.m_fixed_parameter.Emit (depth - 1);
						break;
					case production_kind.g_fixed_parameters_2:
						// emit syntax tree node associated with production
						// fixed-parameters: fixed-parameters ',' fixed-parameter Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_fixed_parameter.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-parameters
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "fixed_parameters (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_fixed_parameters_1:
						// emit syntax tree node associated with production
						// fixed-parameters: fixed-parameter

						str += node.m_fixed_parameter.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_fixed_parameters_2:
						// emit syntax tree node associated with production
						// fixed-parameters: fixed-parameters ',' fixed-parameter Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_fixed_parameter.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-parameters

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-parameters with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					fixed_parameters.production_kind kind = (fixed_parameters.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case fixed_parameters.production_kind.g_fixed_parameters_1:
							// traverse syntax tree node associated with production
							// fixed-parameters: fixed-parameter

							node.m_fixed_parameter.Visit (visitor, appData);
							break;
						case fixed_parameters.production_kind.g_fixed_parameters_2:
							// traverse syntax tree node associated with production
							// fixed-parameters: fixed-parameters ',' fixed-parameter Left

							node.m_comma.Visit (visitor, appData);
							node.m_fixed_parameter.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (fixed_parameters node = this; node != null; node = node.m_fixed_parameters)
			{
				node.parent = parent;
				node.m_fixed_parameter?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule fixed-parameters
		//

		public void _init ()
		{
			m_fixed_parameter = null;
			m_fixed_parameters = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (fixed_parameters p_fixed_parameters, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<fixed_parameters> stack = new Stack<fixed_parameters> ();
			fixed_parameters p_fixed_parameters;
			for (p_fixed_parameters = this; p_fixed_parameters != null; p_fixed_parameters = p_fixed_parameters.m_fixed_parameters)
				stack.Push (p_fixed_parameters);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-parameters

		// counter of all nodes associated with syntax rule fixed-parameters
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-parameters
		[DataMember (Name = "m_fixed_parameter")] public fixed_parameter m_fixed_parameter { get; private set; }
		[DataMember (Name = "m_fixed_parameters")] public fixed_parameters m_fixed_parameters { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-parameters

		// delegate function (callback) prototype associated with syntax rule fixed-parameters
		public delegate bool fixed_parameters_Callback (SyntaxTreeCallbackReason reason, fixed_parameters.production_kind kind, fixed_parameters p_fixed_parameters);

		// event associated with syntax rule fixed-parameters
		public event fixed_parameters_Callback fixed_parameters_Event;

		// event trigger associated with syntax rule fixed-parameters
		public bool Raise_fixed_parameters_Event (SyntaxTreeCallbackReason reason, fixed_parameters.production_kind kind, fixed_parameters p_fixed_parameters)
		{
			bool? status = fixed_parameters_Event?.Invoke (reason, kind, p_fixed_parameters);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-parameters
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-parameters
		//

		public void Traverse (fixed_parameters p_fixed_parameters)
		{
			if (p_fixed_parameters.isLocked())
				return;
			if (Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (fixed_parameters.production_kind) p_fixed_parameters.kind, p_fixed_parameters))
				p_fixed_parameters.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					fixed_parameters.production_kind kind = (fixed_parameters.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case fixed_parameters.production_kind.g_fixed_parameters_1:
								// traverse syntax tree node associated with production
								// fixed-parameters: fixed-parameter

								if (Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_fixed_parameter);
								node.turn_inc ();
								Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case fixed_parameters.production_kind.g_fixed_parameters_2:
								// traverse syntax tree node associated with production
								// fixed-parameters: fixed-parameters ',' fixed-parameter Left

								if (Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_fixed_parameter);
								node.turn_inc ();
								Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (fixed_parameters.production_kind) p_fixed_parameters.kind, p_fixed_parameters);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-parameters
		//

		public void TraverseCommon (fixed_parameters p_fixed_parameters)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_fixed_parameters.kind, p_fixed_parameters))
				p_fixed_parameters.Iterate (null, (node, appData) =>
				{
					fixed_parameters.production_kind kind = (fixed_parameters.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case fixed_parameters.production_kind.g_fixed_parameters_1:
							// traverse syntax tree node associated with production
							// fixed-parameters: fixed-parameter

							TraverseCommon (node.m_fixed_parameter);
							break;
						case fixed_parameters.production_kind.g_fixed_parameters_2:
							// traverse syntax tree node associated with production
							// fixed-parameters: fixed-parameters ',' fixed-parameter Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_fixed_parameter);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_fixed_parameters.kind, p_fixed_parameters);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-parameters

		//
		// create syntax tree node associated with production
		// fixed-parameters: fixed-parameter

		//

		public fixed_parameters fixed_parameters_1 (fixed_parameter p_fixed_parameter)
		{
			fixed_parameters p_fixed_parameters_ref = new fixed_parameters(p_fixed_parameter);
			p_fixed_parameter.parent = p_fixed_parameters_ref;
			Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_parameters.production_kind.g_fixed_parameters_1, p_fixed_parameters_ref);
			return p_fixed_parameters_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-parameters: fixed-parameters ',' fixed-parameter Left

		//

		public fixed_parameters fixed_parameters_2 (fixed_parameters p_fixed_parameters, SyntaxTreeToken p_token, fixed_parameter p_fixed_parameter)
		{
			fixed_parameters p_fixed_parameters_ref = new fixed_parameters(p_fixed_parameters, p_token, p_fixed_parameter);
			p_fixed_parameters.parent = p_fixed_parameters_ref;
			p_token.parent = p_fixed_parameters_ref;
			p_fixed_parameter.parent = p_fixed_parameters_ref;
			Raise_fixed_parameters_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_parameters.production_kind.g_fixed_parameters_2, p_fixed_parameters_ref);
			return p_fixed_parameters_ref;
		}
		#endregion
	};
}
